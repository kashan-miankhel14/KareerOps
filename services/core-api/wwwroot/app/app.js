const evidenceTypes = ["Candidate statement", "Employment record", "Project record", "Certification", "Education record", "Portfolio artifact"];
const claimTypes = ["Skill", "Employment", "Education", "Certification", "Project", "Professional summary"];
const applicationStatuses = ["Awaiting approval", "Applied", "Screening", "Assessment", "Interview", "Offer", "Rejected", "Withdrawn", "Closed"];
const state = { view: "today", theme: localStorage.getItem("kareerops.theme") || "dark", workspace: null, profile: null, evidence: [], claims: [], opportunities: [], actions: [], variants: [], versions: [], approvals: [], applications: [], assessments: new Map() };
const app = document.querySelector("#app");
const toast = document.querySelector("#toast");
let toastTimer;

const escapeHtml = value => String(value ?? "").replace(/[&<>'"]/g, character => ({ "&":"&amp;", "<":"&lt;", ">":"&gt;", "'":"&#39;", '"':"&quot;" })[character]);
const dateText = value => value ? new Date(value).toLocaleDateString(undefined, { month:"short", day:"numeric" }) : "today";
const verifiedEvidence = () => state.evidence.filter(item => item.status === 1);
const verifiedClaims = () => state.claims.filter(item => item.status === 1);
const openActions = () => state.actions.filter(item => item.status === 0);
const pendingApprovals = () => state.approvals.filter(item => item.status === 0);
const assessmentFor = opportunity => state.assessments.get(opportunity?.id)?.[0];

function applyTheme() {
  document.documentElement.dataset.theme = state.theme;
  document.body.dataset.theme = state.theme;
  const themeColor = document.querySelector('meta[name="theme-color"]');
  if (themeColor) themeColor.content = state.theme === "dark" ? "#0b130f" : "#f5f3ea";
}

function toggleTheme() {
  state.theme = state.theme === "dark" ? "light" : "dark";
  localStorage.setItem("kareerops.theme", state.theme);
  applyTheme();
  render();
}

function notify(message, error = false) {
  toast.textContent = message;
  toast.className = `toast show${error ? " error" : ""}`;
  clearTimeout(toastTimer);
  toastTimer = setTimeout(() => { toast.className = "toast"; }, 4200);
}

async function api(path, options = {}) {
  const headers = new Headers(options.headers || {});
  const accessToken = localStorage.getItem("kareerops.accessToken");
  if (accessToken) headers.set("Authorization", `Bearer ${accessToken}`);
  if (state.workspace?.id) headers.set("X-KareerOps-Workspace", state.workspace.id);
  if (options.body) headers.set("Content-Type", "application/json");
  const response = await fetch(path, { ...options, headers });
  if (response.status === 404 && options.allow404) return null;
  if (!response.ok) {
    let detail = `Request failed (${response.status}).`;
    try { detail = (await response.json()).detail || detail; } catch { /* Empty bodies are valid for some HTTP errors. */ }
    throw new Error(detail);
  }
  if (response.status === 204) return null;
  return (response.headers.get("content-type") || "").includes("application/json") ? response.json() : response.text();
}

async function refresh() {
  state.workspace = await api("/api/v1/workspaces/current");
  const [profile, evidence, claims, opportunities, actions, variants, versions, approvals, applications] = await Promise.all([
    api("/api/v1/profile/current", { allow404:true }), api("/api/v1/evidence"), api("/api/v1/claims"), api("/api/v1/opportunities"),
    api("/api/v1/actions"), api("/api/v1/resumes/variants"), api("/api/v1/resumes/versions"), api("/api/v1/approvals"), api("/api/v1/applications")
  ]);
  Object.assign(state, { profile, evidence, claims, opportunities, actions, variants, versions, approvals, applications });
  state.assessments = new Map();
  await Promise.all(opportunities.map(async opportunity => state.assessments.set(opportunity.id, await api(`/api/v1/opportunities/${opportunity.id}/assessments`))));
  render();
}

function nav() {
  return ["today", "opportunities", "evidence", "applications"].map(view => `<button data-view="${view}" ${state.view === view ? 'aria-current="page"' : ""}>${view[0].toUpperCase() + view.slice(1)}</button>`).join("");
}

function journey(active) {
  const steps = ["Discover", "Decide", "Prepare", "Apply", "Learn"];
  return steps.map((step, index) => `<div class="kp-step ${index === active ? "active" : ""}"><strong>0${index + 1}</strong> ${step}</div>`).join("");
}

function row(marker, content, tag) { return `<div class="kp-row"><span class="${marker === "✓" ? "kp-check" : "kp-question"}">${marker}</span><span>${escapeHtml(content)}</span><span class="kp-tag">${escapeHtml(tag)}</span></div>`; }

function lowerPanels() {
  return `<section class="kp-lower">
    <article class="kp-panel"><h3>Evidence</h3><p>Facts are separated from AI suggestions so every career claim remains defensible.</p><strong>${verifiedClaims().length} verified claims</strong><button data-action="open" data-modal="evidence">Open truth ledger ↗</button></article>
    <article class="kp-panel"><h3>Prepare</h3><p>Generate an ATS-friendly Jake resume source from evidence you have already approved.</p><strong>${state.versions.length} resume version${state.versions.length === 1 ? "" : "s"}</strong><button data-action="open" data-modal="resume">Open resume lab ↗</button></article>
    <article class="kp-panel"><h3>Approval</h3><p>The last click stays yours. KareerOps only records an external application after your approval.</p><strong>${pendingApprovals().length} pending approval${pendingApprovals().length === 1 ? "" : "s"}</strong><button data-action="open" data-modal="applications">Open application trail ↗</button></article>
  </section>`;
}

function todayView() {
  const opportunity = state.opportunities[0];
  if (!opportunity) {
    return `<div class="kp-sectionlead"><h2>On your desk</h2><span>Start with one real opportunity</span></div><section class="kp-surface"><div class="kp-empty"><h3>A clearer decision begins with a role.</h3><p>Add an opportunity manually. KareerOps will compare it with the evidence you choose to stand behind, then create a concrete next action.</p><button class="kp-primary" data-action="open" data-modal="opportunity"><span>Add an opportunity</span><span>↗</span></button></div><aside class="kp-insight"><div class="kp-insight-main"><div class="kp-insight-label">Your standard</div><h4>Nothing invented. Nothing sent without you.</h4><p>The studio uses verified evidence for claims and keeps application submission under candidate approval.</p></div></aside></section>${lowerPanels()}`;
  }
  const assessment = assessmentFor(opportunity);
  const explanationRows = assessment?.explanations?.length
    ? assessment.explanations.slice(0, 4).map(explanation => row(explanation.kind === 0 ? "✓" : "?", explanation.title, explanation.kind === 0 ? "Evidence found" : "Needs review")).join("")
    : row("?", "Assess this role against your verified career evidence", "Not assessed yet");
  const nextAction = openActions().find(action => action.relatedEntityId === opportunity.id) || openActions()[0];
  const source = opportunity.sourceUrl ? `<button data-action="source" data-url="${escapeHtml(opportunity.sourceUrl)}">Read full description ↗</button>` : "From a job description you added manually";
  const evidenceLines = verifiedClaims().slice(0, 3).map(claim => `<div class="kp-evidence-line"><span>${escapeHtml(claim.subject)}</span><span>Verified</span></div>`).join("") || `<div class="kp-evidence-line"><span>No verified claim connected yet</span><span>Review</span></div>`;
  const activeStep = state.applications.some(application => application.opportunityId === opportunity.id) ? 3 : assessment ? 1 : 0;
  return `<div class="kp-sectionlead"><h2>On your desk</h2><span>${String(state.opportunities.length).padStart(2, "0")} opportunit${state.opportunities.length === 1 ? "y" : "ies"} awaiting a decision</span></div>
  <section class="kp-surface"><section class="kp-role"><div class="kp-role-meta"><span>Opportunity № ${String(state.opportunities.indexOf(opportunity) + 1).padStart(2, "0")}</span><span>Added by you · ${dateText(opportunity.updatedAt)}</span></div><h3>${escapeHtml(opportunity.title)}</h3><div class="kp-company">${escapeHtml(opportunity.companyName)} · ${escapeHtml(opportunity.location || "Location to confirm")}</div><div class="kp-rule"></div><div class="kp-subtitle">What the role requires</div>${explanationRows}<div class="kp-role-foot"><span>${source}</span><button data-action="open" data-modal="opportunity">Edit opportunity</button></div></section>
  <aside class="kp-insight"><div class="kp-insight-main"><div class="kp-insight-label">Consider next</div><h4>${assessment ? `${assessment.overallFitScore}% fit, with the facts visible.` : "Ground the decision in your evidence."}</h4><p>${escapeHtml(nextAction?.description || (assessment ? "Review the fit assessment, then prepare a candidate-controlled application package when you are ready." : "Create an explainable fit assessment before preparing an application. KareerOps will never turn a guess into a claim."))}</p><button class="kp-primary" data-action="${assessment ? "prepare" : "match"}" data-id="${opportunity.id}" ${assessment && !state.versions.length ? "disabled title=\"Generate a verified resume version first\"" : ""}><span>${assessment ? "Prepare application" : "Assess against my evidence"}</span><span>↗</span></button></div><div class="kp-evidence"><div class="kp-evidence-title">Evidence connected</div>${evidenceLines}</div></aside></section>${lowerPanels()}`;
}

function listView(title, caption, items, empty, action = "") {
  return `<div class="kp-sectionlead"><div><h2>${title}</h2><span>${caption}</span></div>${action}</div><section class="kp-surface"><section class="kp-role"><div class="kp-subtitle">Your record</div><div class="list">${items || `<div class="kp-empty"><h3>${empty}</h3></div>`}</div></section><aside class="kp-insight"><div class="kp-insight-main"><div class="kp-insight-label">KareerOps principle</div><h4>Every move keeps its trail.</h4><p>Career decisions are easier to revisit when the evidence, score, approval, and outcome remain connected.</p></div></aside></section>${lowerPanels()}`;
}

function renderView() {
  if (state.view === "today") return todayView();
  if (state.view === "opportunities") {
    const items = state.opportunities.map(opportunity => { const assessment = assessmentFor(opportunity); return `<div class="mini"><div><b>${escapeHtml(opportunity.title)}</b><br><span>${escapeHtml(opportunity.companyName)} · ${assessment ? `${assessment.overallFitScore}% fit` : "Needs assessment"}</span></div><button data-action="match" data-id="${opportunity.id}">${assessment ? "Reassess" : "Assess"}</button></div>`; }).join("");
    return listView("Opportunities", "Manual intake, explainable fit", items, "Your slate is clear.", `<button class="kp-text-button" data-action="open" data-modal="opportunity">Add opportunity ↗</button>`);
  }
  if (state.view === "evidence") {
    const items = state.evidence.map(evidence => `<div class="mini"><div><b>${escapeHtml(evidence.description.slice(0, 110))}</b><br><span>${escapeHtml(evidenceTypes[evidence.type])} · ${evidence.status === 1 ? "Verified" : "Proposed"}</span></div>${evidence.status === 0 ? `<button data-action="verify-evidence" data-id="${evidence.id}">Verify</button>` : ""}</div>`).join("");
    return listView("Evidence ledger", `${verifiedClaims().length} verified claims are resume-eligible`, items, "No evidence captured yet.", `<button class="kp-text-button" data-action="open" data-modal="evidence">Add evidence or claim ↗</button>`);
  }
  const items = state.applications.map(application => `<div class="mini"><div><b>${applicationStatuses[application.status]}</b><br><span>Updated ${dateText(application.updatedAt)}</span></div>${application.status === 0 ? `<button data-action="record-applied" data-id="${application.id}">Record applied</button>` : ""}</div>`).join("");
  return listView("Application trail", `${pendingApprovals().length} candidate decisions pending`, items, "No applications recorded yet.", `<button class="kp-text-button" data-action="open" data-modal="applications">Review approvals ↗</button>`);
}

function render() {
  applyTheme();
  const firstName = state.profile?.displayName?.split(" ")[0] || "Kashan";
  const title = state.view === "today" ? `Make your next move<br><em>with conviction.</em>` : `Keep your career story<br><em>in your hands.</em>`;
  const headline = state.opportunities[0] ? "One opportunity needs your attention. Review the role against facts you can stand behind." : "Start with a role you care about. The studio will make the next decision legible.";
  const themeLabel = state.theme === "dark" ? "Use light studio" : "Use dark studio";
  const themeGlyph = state.theme === "dark" ? "☼" : "◐";
  app.innerHTML = `<div class="kp-app" aria-label="KareerOps decision studio"><header class="kp-top"><div class="kp-topline"><div class="kp-brand"><div class="kp-brandmark">k</div><div class="kp-wordmark">kareerops</div></div><nav class="kp-topnav" aria-label="Main navigation">${nav()}</nav><div class="kp-utilities"><button class="theme-toggle" data-action="theme" aria-label="${themeLabel}" title="${themeLabel}"><span aria-hidden="true">${themeGlyph}</span><span>${state.theme}</span></button><button class="kp-account" data-action="open" data-modal="profile" aria-label="Edit career profile"><span>${escapeHtml(state.profile?.displayName || `${firstName} Saeed`)}</span><div class="kp-avatar">${escapeHtml(firstName.slice(0, 1) + "S")}</div></button></div></div><div class="kp-headline"><div><div class="kp-overline">The decision studio · ${new Date().toLocaleDateString(undefined, { day:"numeric", month:"long" })}</div><h1>${title}</h1></div><p class="kp-headline-note">${headline}</p></div><div class="kp-steps" aria-label="Career journey">${journey(state.view === "applications" ? 3 : state.versions.length ? 2 : state.opportunities.length ? 1 : 0)}</div></header><main class="kp-main">${renderView()}<div class="kp-footer"><b>A clearer decision, grounded in your work.</b><span>Nothing is applied for or sent without your approval.</span></div></main></div><div id="modal" class="modal" hidden></div>`;
}

function modal(title, content) { return `<div class="modal-card"><div class="modal-top"><div><div class="kp-overline">KareerOps studio</div><h2>${title}</h2></div><button class="close" data-action="close" aria-label="Close">×</button></div>${content}</div>`; }
function evidenceChoices() { return state.evidence.length ? state.evidence.map(evidence => `<label class="choice"><input type="checkbox" name="evidenceId" value="${evidence.id}"><span>${escapeHtml(evidence.description.slice(0, 100))}</span></label>`).join("") : `<p>Capture evidence before you create a claim.</p>`; }

function openModal(kind) {
  const container = document.querySelector("#modal");
  let content = ""; let title = "";
  if (kind === "profile") { title = "Your career signal"; content = `<form id="profile-form" class="form-grid"><label class="full">Name<input name="displayName" maxlength="200" required value="${escapeHtml(state.profile?.displayName || "Kashan Saeed")}"></label><label class="full">Headline<input name="headline" maxlength="500" value="${escapeHtml(state.profile?.headline || "")}" placeholder="Career operations builder"></label><div class="form-actions full"><button class="secondary" data-action="close" type="button">Cancel</button><button class="kp-primary" type="submit"><span>Save profile</span><span>↗</span></button></div></form>`; }
  if (kind === "opportunity") { title = "Add an opportunity"; content = `<form id="opportunity-form" class="form-grid"><label>Role title<input name="title" required maxlength="300" placeholder="Cloud Engineer"></label><label>Company<input name="companyName" required maxlength="300" placeholder="Northstar Systems"></label><label>Location<input name="location" maxlength="300" placeholder="Remote, Pakistan"></label><label>Source URL<input name="sourceUrl" maxlength="2000" type="url" placeholder="https://"></label><label class="full">Role description<textarea name="description" required maxlength="20000" placeholder="Paste the part of the job description that matters."></textarea></label><div class="form-actions full"><button class="secondary" data-action="close" type="button">Cancel</button><button class="kp-primary" type="submit"><span>Place on my desk</span><span>↗</span></button></div></form>`; }
  if (kind === "evidence") { title = "Truth ledger"; content = `<form id="evidence-form" class="form-grid"><label>Evidence type<select name="type">${evidenceTypes.map((name, index) => `<option value="${index}" ${index === 2 ? "selected" : ""}>${name}</option>`).join("")}</select></label><label>Source reference<input name="sourceReference" maxlength="2000" placeholder="Portfolio URL or project"></label><label class="full">What does it prove?<textarea name="description" required maxlength="4000" placeholder="Describe the concrete work, outcome, or credential."></textarea></label><div class="form-actions full"><button class="kp-primary" type="submit"><span>Add evidence</span><span>↗</span></button></div></form><div class="kp-rule"></div><form id="claim-form" class="form-grid"><label>Claim type<select name="type">${claimTypes.map((name,index) => `<option value="${index}">${name}</option>`).join("")}</select></label><label>Claim subject<input name="subject" required maxlength="300" placeholder="AWS infrastructure"></label><label class="full">Normalized value<input name="normalizedValue" required maxlength="2000" placeholder="Designed and operated AWS infrastructure"></label><div class="full"><label>Supporting evidence</label><div class="choice-list">${evidenceChoices()}</div></div><div class="form-actions full"><button class="kp-primary" type="submit"><span>Create claim</span><span>↗</span></button></div></form><div class="kp-rule"></div><div class="list">${state.claims.map(claim => `<div class="mini"><div><b>${escapeHtml(claim.subject)}</b><br><span>${claim.status === 1 ? "Verified" : "Proposed"}</span></div>${claim.status === 0 ? `<button data-action="verify-claim" data-id="${claim.id}">Verify</button>` : ""}</div>`).join("") || "No claims yet."}</div>`; }
  if (kind === "resume") { title = "Resume lab"; content = `<p>Create a role-specific ATS-friendly Jake resume source. Only verified claims can enter it.</p><form id="resume-form" class="form-grid"><label>Variant name<input name="name" required maxlength="200" placeholder="Cloud engineering"></label><label>Target role<input name="targetRole" maxlength="300" placeholder="Cloud Engineer"></label><div class="form-actions full"><button class="kp-primary" type="submit"><span>Create variant</span><span>↗</span></button></div></form><div class="kp-rule"></div><div class="list">${state.variants.map(variant => `<div class="mini"><div><b>${escapeHtml(variant.name)}</b><br><span>${escapeHtml(variant.targetRole || "General")} · Jake ATS</span></div><button data-action="generate-resume" data-id="${variant.id}">Generate</button></div>`).join("") || "No resume variants yet."}</div>`; }
  if (kind === "applications") { title = "Candidate approval desk"; content = `<div class="list">${pendingApprovals().map(approval => `<div class="mini"><div><b>Application ready for approval</b><br><span>Expires ${dateText(approval.expiresAt)}</span></div><button data-action="approve" data-id="${approval.id}">Approve</button></div>`).join("") || "No approval requests waiting."}</div><div class="kp-rule"></div><div class="list">${state.applications.map(application => `<div class="mini"><div><b>${applicationStatuses[application.status]}</b><br><span>Updated ${dateText(application.updatedAt)}</span></div>${application.status === 0 ? `<button data-action="record-applied" data-id="${application.id}">Record applied</button>` : ""}</div>`).join("") || "No application trail yet."}</div>`; }
  container.innerHTML = modal(title, content); container.hidden = false;
}
function closeModal() { const container = document.querySelector("#modal"); if (container) { container.hidden = true; container.innerHTML = ""; } }

async function after(work) { try { await work(); await refresh(); } catch (error) { notify(error.message, true); } }

app.addEventListener("click", event => {
  const button = event.target.closest("button"); if (!button) return;
  const action = button.dataset.action; const id = button.dataset.id;
  if (button.dataset.view) { state.view = button.dataset.view; render(); return; }
  if (action === "open") { openModal(button.dataset.modal); return; }
  if (action === "theme") { toggleTheme(); return; }
  if (action === "close") { closeModal(); return; }
  if (action === "source") { window.open(button.dataset.url, "_blank", "noopener"); return; }
  if (action === "match") after(async () => { await api(`/api/v1/opportunities/${id}/match`, { method:"POST" }); notify("Fit assessment created. The score keeps its explanation."); });
  if (action === "prepare") after(async () => { const resume = state.versions[0]; if (!resume) throw new Error("Generate a verified resume version before preparing an application."); await api(`/api/v1/opportunities/${id}/prepare-application`, { method:"POST", body:JSON.stringify({ resumeVersionId:resume.id }) }); notify("Application package is ready for your approval."); });
  if (action === "verify-evidence") after(() => api(`/api/v1/evidence/${id}/verify`, { method:"POST", body:JSON.stringify({ reason:"Candidate reviewed this source in KareerOps." }) }));
  if (action === "verify-claim") after(() => api(`/api/v1/claims/${id}/verify`, { method:"POST", body:JSON.stringify({ reason:"Candidate confirmed the linked verified evidence supports this claim." }) }));
  if (action === "generate-resume") after(async () => { await api(`/api/v1/resumes/variants/${id}/generate`, { method:"POST" }); closeModal(); notify("A versioned Jake ATS resume source was generated."); });
  if (action === "approve") after(async () => { await api(`/api/v1/approvals/${id}/approve`, { method:"POST", body:JSON.stringify({ reason:"Candidate approved this exact application package." }) }); closeModal(); notify("Approval recorded. Submission remains under your control."); });
  if (action === "record-applied") after(async () => { await api(`/api/v1/applications/${id}/transition`, { method:"POST", body:JSON.stringify({ newStatus:1, reason:"Candidate recorded an external application submission." }) }); closeModal(); notify("External application submission recorded."); });
});

app.addEventListener("submit", event => {
  const form = event.target; if (!(form instanceof HTMLFormElement)) return; event.preventDefault(); const data = new FormData(form);
  if (form.id === "profile-form") after(async () => { await api("/api/v1/profile/current", { method:"PUT", body:JSON.stringify({ displayName:data.get("displayName"), headline:data.get("headline") || null }) }); closeModal(); notify("Profile signal saved."); });
  if (form.id === "opportunity-form") after(async () => { await api("/api/v1/opportunities/manual", { method:"POST", body:JSON.stringify({ title:data.get("title"), companyName:data.get("companyName"), location:data.get("location") || null, sourceUrl:data.get("sourceUrl") || null, description:data.get("description") }) }); closeModal(); notify("Opportunity placed on your desk."); });
  if (form.id === "evidence-form") after(async () => { await api("/api/v1/evidence", { method:"POST", body:JSON.stringify({ type:Number(data.get("type")), description:data.get("description"), sourceReference:data.get("sourceReference") || null, validFrom:null, validTo:null }) }); notify("Evidence added. Review it before it becomes a usable claim."); openModal("evidence"); });
  if (form.id === "claim-form") after(async () => { const evidenceIds = data.getAll("evidenceId"); if (!evidenceIds.length) throw new Error("Select at least one supporting evidence record."); await api("/api/v1/claims", { method:"POST", body:JSON.stringify({ type:Number(data.get("type")), subject:data.get("subject"), normalizedValue:data.get("normalizedValue"), evidenceIds }) }); notify("Claim created. Verify it when the evidence is verified."); openModal("evidence"); });
  if (form.id === "resume-form") after(async () => { await api("/api/v1/resumes/variants", { method:"POST", body:JSON.stringify({ name:data.get("name"), targetRole:data.get("targetRole") || null }) }); notify("Resume variant created."); openModal("resume"); });
});

function renderAuth(message) {
  applyTheme();
  app.innerHTML = `<section class="auth-shell"><div><p class="eyebrow">KareerOps / Sign in</p><h1>The decision studio<br><em>awaits your story.</em></h1><div class="auth-card"><p>${escapeHtml(message || "Configure Cognito for the hosted environment, then provide a valid access token.")}</p><form id="token-form" class="form-grid"><label class="full">Cognito access token<input name="token" type="password" autocomplete="off" placeholder="Paste a short-lived access token"></label><div class="form-actions full"><button class="kp-primary" type="submit"><span>Connect workspace</span><span>↗</span></button></div></form></div></div></section>`;
  document.querySelector("#token-form").addEventListener("submit", async event => { event.preventDefault(); const token = new FormData(event.currentTarget).get("token").trim(); if (!token) return; localStorage.setItem("kareerops.accessToken", token); await boot(); });
}

async function boot() { try { await api("/api/v1/development/bootstrap", { method:"POST" }); await refresh(); } catch (error) { renderAuth(error.message); } }
applyTheme();
boot();
