#!/bin/bash

set -x
sudo ./install_azure_cli.sh
sudo ./install_terraform.sh

cd ./terraform/

sudo terraform init
charset=$(file -i ../secrets/universal_key.pub | awk -F'charset=' '{print $2}')
iconv -f $charset -t utf-8 ../secrets/universal_key.pub -o ../secrets/universal_key.pub
sudo terraform plan -out=backup.tfplan
sudo terraform apply --auto-approve > terraform_apply.log