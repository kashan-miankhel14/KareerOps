using System.Security.Cryptography;
using System.Text;
using KareerOps.CoreApi.Opportunities;

namespace KareerOps.CoreApi.Applications;

public static class ApplicationWorkflowPolicy
{
    public static bool CanTransition(ApplicationStatus from, ApplicationStatus to) => (from, to) switch
    {
        (ApplicationStatus.AwaitingApproval, ApplicationStatus.Applied or ApplicationStatus.Withdrawn or ApplicationStatus.Closed) => true,
        (ApplicationStatus.Applied, ApplicationStatus.Screening or ApplicationStatus.Assessment or ApplicationStatus.Interview or ApplicationStatus.Offer or ApplicationStatus.Rejected or ApplicationStatus.Withdrawn or ApplicationStatus.Closed) => true,
        (ApplicationStatus.Screening, ApplicationStatus.Assessment or ApplicationStatus.Interview or ApplicationStatus.Offer or ApplicationStatus.Rejected or ApplicationStatus.Withdrawn or ApplicationStatus.Closed) => true,
        (ApplicationStatus.Assessment, ApplicationStatus.Interview or ApplicationStatus.Offer or ApplicationStatus.Rejected or ApplicationStatus.Withdrawn or ApplicationStatus.Closed) => true,
        (ApplicationStatus.Interview, ApplicationStatus.Offer or ApplicationStatus.Rejected or ApplicationStatus.Withdrawn or ApplicationStatus.Closed) => true,
        (ApplicationStatus.Offer, ApplicationStatus.Withdrawn or ApplicationStatus.Closed) => true,
        _ => false
    };

    public static string CreateFingerprint(CareerApplication application, Opportunity opportunity)
    {
        var value = $"{application.Id:N}|{application.OpportunityId:N}|{application.ResumeVersionId:N}|{opportunity.UpdatedAt:O}";
        return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(value)));
    }
}
