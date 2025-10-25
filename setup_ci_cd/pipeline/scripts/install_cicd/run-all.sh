#!/bin/bash


path=./install_cicd/

set -x

#install gitlab
sudo ${path}gitlab/run.sh

# #install sonarqube
sudo ${path}sonarqube/run.sh

# #install dependency check database 
sudo ${path}dependency-check-db/run.sh

# #install jira
sudo ${path}jira/run.sh

# # #install confluence
# sudo ${path}confluence/run.sh

# # #install splunk
sudo ${path}splunk/run.sh

#install nginx
sudo ${path}nginx/run.sh