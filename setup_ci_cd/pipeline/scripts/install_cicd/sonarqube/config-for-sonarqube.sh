#!/bin/bash

SCRIPT_PATH="$(realpath "$0")"
SCRIPT_DIRPATH="$(dirname "$(realpath "$0")")"
echo "$SCRIPT_PATH"
echo "$SCRIPT_DIRPATH"

sudo sysctl -w vm.max_map_count=262144

# la reboot se pierde setarea de mai sus asa ca s-a configurat in crontab aceasta intrare
command="@reboot sleep 10 && sudo $SCRIPT_PATH >> $SCRIPT_DIRPATH/log-config-for-sonarqube.txt"
(crontab -l 2>/dev/null | grep -qF "$command") || (crontab -l 2>/dev/null; echo "$command") | crontab -