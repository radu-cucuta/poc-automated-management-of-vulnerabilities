#!/bin/bash

#############1
set -x

sudo docker compose --env-file ./install_cicd/.env -f ./install_cicd/confluence/docker-compose.yml up -d  --remove-orphans --force-recreate

