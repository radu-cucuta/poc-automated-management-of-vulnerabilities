#!/bin/bash


if command -v docker compose &> /dev/null
then
    echo "[CHECKED] 'docker compose' plugin is already installed."
    exit 0
else
    echo "[UNCHECKED] 'docker compose' plugin is not installed."
fi

set -x

#############1
sudo apt-get update -y
sudo apt-get install docker-compose-plugin -y

###############2
sudo docker compose version