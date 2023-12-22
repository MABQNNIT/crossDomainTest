Certifikater opdates
--------------------

1. Opdater certifikater
1.1 ssl_config\wildcard.star.localhost_20260916.pfx
1.2 ssl_config\ca\StarLocalhostCA__20260916.crt
2. Hent localDevEnvTemplates
2.1. git clone https://dev.azure.com/STARPLATFORM/STAR/_git/localDevEnvTemplates
3. cd localDevEnvTemplates
4. cd initcontainer
5. Byg docker image
5.1 docker-compose -f .\docker-compose.initcontainer.yml up -d
6. find ContainerID 
6.1 docker container ls --all
7. Find versionsnummer 
7.1 gamle nummer + 1 (https://portal.azure.com/#view/Microsoft_Azure_ContainerRegistries/RepositoryBlade/id/%2Fsubscriptions%2F3195e9fd-2e52-499d-8f6e-dbfdbfa9b26e%2FresourceGroups%2Fstarplatform-utils%2Fproviders%2FMicrosoft.ContainerRegistry%2Fregistries%2Fstarplatform/repository/initcontainer)
8. Byg nyt image, med tag, ud fra den kørende container
8.1 docker commit <container> starplatform.azurecr.io/initcontainer:temp<versionsnummer>
9. Push image til repo.
9.1 docker push starplatform.azurecr.io/initcontainer:temp<versionsnummer>


