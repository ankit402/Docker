Create a small Dockerfile in any empty folder:

FROM mcr.microsoft.com/mssql/server:2022-latest

USER root

RUN cat /proc/sys/kernel/random/uuid | tr -d '-' > /etc/machine-id \
    && chmod 444 /etc/machine-id

USER mssql
Then build it from that folder:

docker build -t mssql-server-with-machine-id:2022 .
Check the machine-id:

docker run --rm --entrypoint cat mssql-server-with-machine-id:2022 /etc/machine-id
Run SQL Server from your new image:

docker run -d `
  --name sql2022 `
  -e "ACCEPT_EULA=Y" `
  -e "MSSQL_SA_PASSWORD=YourStrong!Passw0rd" `
  -p 1433:1433 `
  mssql-server-with-machine-id:2022
Important: every container created from this custom image will have the same /etc/machine-id. If you want a unique one per container, set it at container startup instead of during image build.