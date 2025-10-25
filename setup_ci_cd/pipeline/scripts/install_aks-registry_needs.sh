#!/bin/bash

set -x

#########
sudo apt-get update -y
sudo apt install apache2-utils -y
sudo mkdir -p /etc/docker/registry
sudo htpasswd -bBc /etc/docker/registry/htpasswd root Salut123
