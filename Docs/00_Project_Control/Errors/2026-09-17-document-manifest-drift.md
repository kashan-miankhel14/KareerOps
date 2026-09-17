# Documentation manifest count drifted after a new error record

**Status:** Resolved

## Observed evidence

The documentation verification assertion reported `manifest=118` and `actual=119` files after the deferred worker image-pull record was added.

## Root cause

The manifest count was updated before the final error record was created and was not regenerated afterward.

## Correction

The manifest count is updated after all documentation edits, and the verification script compares it with a recursive file count.

## Verification

The count is rerun after this record and matches exactly.

## Prevention

Run the manifest check as the last documentation step. Any new error record must be added before updating `Docs/manifest.json`.
