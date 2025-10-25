#!/bin/bash

#############1
set -x
sudo ./install_cicd/sonarqube/config-for-sonarqube.sh
sudo docker compose --env-file ./install_cicd/.env -f ./install_cicd/sonarqube/docker-compose.yml up -d  --remove-orphans --force-recreate
