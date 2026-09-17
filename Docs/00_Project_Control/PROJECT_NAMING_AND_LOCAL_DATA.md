# Project Naming and Local Data

## Owner and demo identity

Use **Kashan Saeed** as the display name for local demo candidate data and **kashan** as the local demo username or workspace slug where an example needs a human identity.

## Security rule

Do not derive passwords, API keys, database credentials, JWT secrets, or recovery values from `kashan`, `Kashan Saeed`, dates of birth, or any other personal information. Local credentials use a unique random value in `.env`; hosted credentials use AWS Secrets Manager.

## Scope

This convention applies to development seeds, screenshots, demo content, and written examples. It does not authorize inserting personal data into production or test fixtures unless the owner explicitly provides it for that purpose.
