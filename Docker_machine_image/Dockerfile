FROM mcr.microsoft.com/mssql/server:2022-latest

USER root

RUN cat /proc/sys/kernel/random/uuid | tr -d '-' > /etc/machine-id \
    && chmod 444 /etc/machine-id

USER mssql