# FROM fluent/fluentd:edge-debian

FROM fluent/fluentd:v1.15-debian

USER root

# Install build dependencies for compiling native extensions
RUN apt-get update && \
    apt-get install -y --no-install-recommends \
    build-essential \
    libffi-dev \
    ruby-dev \
    gcc \
    make && \
    rm -rf /var/lib/apt/lists/*

# Make sure the fluent.conf file is present

RUN ["gem", "install", "fluent-plugin-kubernetes_metadata_filter"]
RUN ["gem", "install", "fluent-plugin-splunk-hec"]
RUN ["gem", "install", "fluent-plugin-http"]
RUN ["gem", "install", "fluent-plugin-parser"]
RUN ["gem", "install", "fluent-plugin-syslog"]
RUN ["gem", "install", "fluent-plugin-grep"]

RUN mkdir /index
RUN touch /index/fluentd-containers.log.pos
RUN chown fluent:fluent /index/fluentd-containers.log.pos
RUN chmod 666 /index/fluentd-containers.log.pos


USER fluent

COPY fluentd.conf /fluentd/etc/fluent.conf
