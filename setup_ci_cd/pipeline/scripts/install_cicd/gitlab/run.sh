#!/bin/bash

#############1
set -x

sudo docker compose --env-file ./install_cicd/.env -f ./install_cicd/gitlab/docker-compose.yml up -d  --remove-orphans --force-recreate


##how to see root password
(sudo docker container exec -it gitlab  cat /etc/gitlab/initial_root_password) | grep Password:

#ia certificatul generat automat in gitlab pentru container registry jwt sign si il descarca local
sudo docker cp gitlab:/var/opt/gitlab/registry/gitlab-registry.crt ./install_cicd/gitlab/certs/certs_registry/gitlab-registry.crt
#gitlab registry are mapata calea catre unde este descarcat certificatul si va fi actualizat certificatul 
#la restart container, pentru a verifica semnatura jwt de la gitlab
sudo docker restart gitlab-registry


sudo docker compose --env-file ./install_cicd/.env -f ./install_cicd/gitlab/gitlab-ops/docker-compose.yml up -d  --remove-orphans --force-recreate

##how to see root password
(sudo docker container exec -it gitlab-ops  cat /etc/gitlab/initial_root_password) | grep Password:
