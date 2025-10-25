#!/bin/bash
set -x

#1. Install docker
sudo ./install_docker/docker-ubuntu.sh

#2. Install docker compose plugin
sudo ./install_docker\ compose/docker\ compose.sh

#3 aks-registry auth
sudo ./install_aks-registry_needs.sh

#4. Install CICD
sudo ./install_cicd/run-all.sh

#5. Install registry for kubernetes tools
sudo ./install_aks-registry_needs.sh

#6. Install trivy-ui kubernetes
sudo docker build -t trivy-ui:latest ./install_trivy_ui