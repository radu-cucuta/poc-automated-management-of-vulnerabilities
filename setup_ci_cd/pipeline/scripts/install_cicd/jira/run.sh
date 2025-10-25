#!/bin/bash

#############1
set -x

sudo docker compose --env-file ./install_cicd/.env -f ./install_cicd/jira/docker-compose.yml up -d  --remove-orphans --force-recreate
