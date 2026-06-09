# SQL Server Docker Image With `/etc/machine-id`

This document explains how to build a custom SQL Server 2022 Docker image where `/etc/machine-id` is populated.

Base image:

```text
mcr.microsoft.com/mssql/server:2022-latest
```

## 1. Create Dockerfile

Create a file named `Dockerfile`:

```dockerfile
FROM mcr.microsoft.com/mssql/server:2022-latest

USER root

RUN cat /proc/sys/kernel/random/uuid | tr -d '-' > /etc/machine-id \
    && chmod 444 /etc/machine-id

USER mssql
```

The SQL Server image does not include `dbus-uuidgen`, so this uses Linux's built-in random UUID source:

```text
/proc/sys/kernel/random/uuid
```

The command removes hyphens so the value matches the normal machine-id format:

```text
32 hexadecimal characters
```

## 2. Build the Custom Image

Run this command from the folder containing the `Dockerfile`:

```powershell
docker build -t mssql-server-with-machine-id:2022 .
```

## 3. Verify the Machine ID

After the image is built, verify that `/etc/machine-id` is populated:

```powershell
docker run --rm --entrypoint cat mssql-server-with-machine-id:2022 /etc/machine-id
```

Expected output example:

```text
48ccb8651c574e25b750873ce3f59692
```

## 4. Run SQL Server

Run a container from the custom image:

```powershell
docker run -d `
  --name sql2022 `
  -e "ACCEPT_EULA=Y" `
  -e "MSSQL_SA_PASSWORD=YourStrong!Passw0rd" `
  -p 1433:1433 `
  mssql-server-with-machine-id:2022
```

Check that the container is running:

```powershell
docker ps
```

Check the machine-id inside the running container:

```powershell
docker exec sql2022 cat /etc/machine-id
```

## 5. Important Notes

When `/etc/machine-id` is generated during image build, every container created from that custom image will have the same machine-id.

This is useful if you need one fixed ID baked into the image.

If you need a unique machine-id for every container, do not generate it in the Dockerfile. Instead, write it when the container starts or mount a machine-id file into the container.

## 6. Fix an Existing Running Container

If a container already exists and `/etc/machine-id` is blank, update it with:

```powershell
docker exec --user root <container_id_or_name> sh -c "cat /proc/sys/kernel/random/uuid | tr -d '-' > /etc/machine-id && chmod 444 /etc/machine-id && cat /etc/machine-id"
```

Example:

```powershell
docker exec --user root sql2022 sh -c "cat /proc/sys/kernel/random/uuid | tr -d '-' > /etc/machine-id && chmod 444 /etc/machine-id && cat /etc/machine-id"
```

This changes only that existing container. If the container is deleted and recreated from the original Microsoft image, `/etc/machine-id` will be blank again.

## 7. Optional: Commit an Existing Fixed Container

If you already fixed a running container and want to save it as a new image:

```powershell
docker commit <container_id_or_name> mssql-server-with-machine-id:2022
```

Example:

```powershell
docker commit sql2022 mssql-server-with-machine-id:2022
```

Then verify:

```powershell
docker run --rm --entrypoint cat mssql-server-with-machine-id:2022 /etc/machine-id
```
