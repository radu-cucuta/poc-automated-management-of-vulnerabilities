#!/bin/sh
###################################################################
# Récuperer le token d'enregistrement du runner via ce lien:
# http://localhost:8080/root/${project}/settings/ci_cd
# Benoit Petit: https://github.com/benoitpetit
###################################################################

# modifier avec votre token
# authentication_token=glrt-RNeccZg1rGZyzJm2yDQ2
authentication_token=glrt-t1_4iJsXD2ALZbGomizWYmT
url=http://localhost
gitlab_runner_name=gitlab-gitlab-runner-

#get self-signed certificate from gitlab
# openssl s_client -showcerts -connect localhost:443  </dev/null 2>/dev/null | openssl x509 -outform PEM  > gitlab.crt
# openssl x509 -in gitlab.crt -text -noout

# openssl s_client -connect localhost:443 -showcerts </dev/null 2>/dev/null | sed -e '/-----BEGIN/,/-----END/!d' | sudo tee "gitlab.crt" >/dev/null


# add certificate to trusted certificates
# sudo mkdir -p /usr/local/share/ca-certificates/
# sudo rm /usr/local/share/ca-certificates/gitlab.crt
# # sudo update-ca-certificates
# sudo cp gitlab.crt /usr/local/share/ca-certificates/
# sudo update-ca-certificates

# # cat gitlab.crt | sed -e '/-----BEGIN/,/-----END/!d' > gitlab.crt
# cat gitlab.crt
# # # mkdir -p 
# docker exec -it gitlab-gitlab-runner-1 /bin/bash -c "mkdir -p /usr/local/share/ca-certificates/"
# docker cp gitlab.crt gitlab-gitlab-runner-1:/usr/local/share/ca-certificates
# docker exec -it gitlab-gitlab-runner-1 /bin/bash -c "update-ca-certificates"
for i in $(seq 1 4)
do

  docker exec -it ${gitlab_runner_name}$i \
    gitlab-runner register \
      --url ${url}  \
      --token ${authentication_token} \
      --non-interactive \
      --executor "docker" \
      --description "My Docker Runner" \
      --docker-image "alpine" \
      --docker-privileged \
      --docker-network-mode 'host' \
      --docker-volumes /var/run/docker.sock:/var/run/docker.sock \
      --docker-volumes /tmp/.X11-unix:/tmp/.X11-unix \
      --docker-volumes /home/runner/testing-assets:/data:rw 

      # docker priviliged e necesar pentru a copia fisiere etc...
      # docker network mode host e necesar daca esti cu runnerii pe aceeasi masina ca server-ul si trebuie sa accesezi repository-ul de git pentru build de exemplu
      # --tls-ca-file=/etc/gitlab-runner/certs/gitlab.crt

done