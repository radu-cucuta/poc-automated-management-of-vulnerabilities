#/bin/sh

set -x

sudo apt update
sudo apt install -y ansible
ansible --version
ansible-galaxy collection install community.crypto
chmod 600 ./secrets/universal_key.pem
