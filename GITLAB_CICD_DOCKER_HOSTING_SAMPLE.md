# GitLab CI/CD Docker Hosting Sample

This sample shows how to build NanoPerso Docker images in GitLab CI/CD, verify the custom SQL Server image has `/etc/machine-id`, push images to the GitLab registry, and deploy them to a Docker host.

## Files Added

| File | Purpose |
|---|---|
| `.gitlab-ci.hosting.sample.yml` | Complete sample CI/CD pipeline with build, verify, and deploy stages. |
| `deploy/hosting/docker-compose.sample.yml` | Docker Compose file used on the hosting server. |
| `deploy/hosting/.env.sample` | Example environment values for local/manual hosting. |
| `deploy/mssql/Dockerfile` | Updated to generate `/etc/machine-id` during image build. |

## GitLab Variables

Configure these in GitLab:

```text
Settings > CI/CD > Variables
```

Required registry variables:

```text
DEPLOY_REGISTRY_USER
DEPLOY_REGISTRY_TOKEN
```

Required hosting variables:

```text
HOST_SSH_HOST
HOST_SSH_USER
HOST_SSH_PRIVATE_KEY
HOST_APP_DIR
```

Required application variables:

```text
MSSQL_SA_PASSWORD
API_CONNECTION_STRING
KMS_CONNECTION_STRING
WORKER_CONNECTION_STRING
```

Example:

```text
HOST_SSH_HOST=10.10.10.20
HOST_SSH_USER=deploy
HOST_APP_DIR=/opt/nanoperso
```

## Use The Sample Pipeline

Option 1: copy the sample into the active GitLab pipeline:

```powershell
Copy-Item .gitlab-ci.hosting.sample.yml .gitlab-ci.yml
```

Option 2: include it from your existing `.gitlab-ci.yml`:

```yaml
include:
  - local: .gitlab-ci.hosting.sample.yml
```

Use option 2 only after checking for duplicate job names or stage conflicts.

## Manual Hosting Test

On the hosting server:

```bash
mkdir -p /opt/nanoperso
cd /opt/nanoperso
```

Copy these files to the server:

```text
deploy/hosting/docker-compose.sample.yml
deploy/hosting/.env.sample
```

Rename `.env.sample` to `.env` and update all passwords/connection strings:

```bash
mv .env.sample .env
```

Login to the registry:

```bash
docker login registry.omaemirates.com
```

Start the stack:

```bash
docker compose -f docker-compose.sample.yml --env-file .env pull
docker compose -f docker-compose.sample.yml --env-file .env up -d
```

Check containers:

```bash
docker compose -f docker-compose.sample.yml --env-file .env ps
```

Verify SQL Server machine-id:

```bash
docker exec nanoperso-mssql cat /etc/machine-id
```

The value should be 32 hexadecimal characters.

## Notes

- The sample deploy job is `manual` so hosting does not happen automatically on every push.
- The SQL Server image receives one machine-id at image build time. Every container created from the same image tag will share that value.
- Do not hardcode production passwords in YAML. Store them as masked GitLab CI/CD variables.
