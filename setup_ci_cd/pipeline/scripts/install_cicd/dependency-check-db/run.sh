#!/bin/bash

#############1
set -x
sudo docker compose --env-file ./install_cicd/.env -f ./install_cicd/dependency-check-db/docker-compose.yml up -d  --remove-orphans --force-recreate
