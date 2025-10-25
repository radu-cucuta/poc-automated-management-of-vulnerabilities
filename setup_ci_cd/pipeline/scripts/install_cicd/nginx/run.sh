#!/bin/bash

#############1
set -x
# sudo ./install_cicd/nginx/create-ss-cert.sh
sudo docker compose --env-file ./install_cicd/.env -f ./install_cicd/nginx/docker-compose.yml up -d  --remove-orphans --force-recreate

