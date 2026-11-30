# Acme.App

Starter for a new repository created with GitHub's **Use this template**. It is a .NET Aspire app: an ASP.NET Core API, a Vue frontend, Postgres, and a staging deploy to AWS (ECS Fargate, Aurora PostgreSQL, Terraform).

`Acme` and `Acme.App` are placeholders. Rename them before adding product code.

## Make it yours

Search the repository and replace:

| Find | Replace with |
| --- | --- |
| `Acme.App` | Your company and product, for example `Contoso.Billing` |
| `Acme_App` | That same name, with underscores. Aspire generates the AppHost project type this way |
| `acme` | A short slug for the database, connection string, ECR repositories, and Terraform resource names |
| `Acme` | The product name shown in the UI |

Project folders follow the namespace: `Acme.App.Api`, `Acme.App.Data`, `Acme.App.AppHost`, `Acme.App.ServiceDefaults`, and `Acme.App.Tests`. The frontend is `web`.

## Run it locally

Install the Aspire workload if you do not have it: `dotnet workload install aspire`.

From the repository root, run `aspire run`. Aspire starts Postgres and the Vite dev server. If Node fails to start, run `npm i` in `web`.

Create a local JWT signing key for `Acme.App.Api`:

```sh
dotnet user-secrets set "Jwt:SigningKey" "$(openssl rand -base64 48)" --project Acme.App.Api
```

Building the API writes an OpenAPI document to `web/openapi/acme-api.json`. From `web`, run `npm run gen:api` to regenerate the fetch client.

## Staging on AWS

`infrastructure/bootstrap` creates the Terraform state bucket, the `acme-api` and `acme-migrate` ECR repositories, and the GitHub Actions role. Apply it with `github_repo` set to `owner/name`. That value has to match the `sub` claim GitHub Actions sends for the `staging` environment.

The staging stack uses a partial S3 backend. Initialize it with the bucket from bootstrap:

```sh
terraform init -backend-config="bucket=acme-tfstate-ACCOUNT_ID"
```

Copy `infrastructure/envs/staging/staging.tfvars.sample` and fill in the certificate and database engine version. Keep account IDs and admin CIDRs out of git.

`.github/workflows/staging.yml` tests the app, publishes the container images, and applies the staging stack. It expects `vars.AWS_ROLE_ARN`, `vars.ENGINE_VERSION`, and `secrets.ADMIN_CIDRS`.
