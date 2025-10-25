# Start with a base image that includes a package manager and JDK
FROM openjdk:23-jdk-slim-bullseye AS builder

# Install dependencies
RUN apt-get update && apt-get install -y --no-install-recommends \
    wget \
    unzip && \
    rm -rf /var/lib/apt/lists/*

# Download and install OWASP Dependency-Check
WORKDIR /tmp
RUN wget https://github.com/jeremylong/DependencyCheck/releases/download/v10.0.3/dependency-check-10.0.3-release.zip && \
    unzip dependency-check-10.0.3-release.zip && \
    mv dependency-check /usr/share/dependency-check && \
    rm dependency-check-10.0.3-release.zip
# Download and install MySQL JDBC Driver
RUN wget https://repo1.maven.org/maven2/mysql/mysql-connector-java/8.0.30/mysql-connector-java-8.0.30.jar  &&\
    cp mysql-connector-java-8.0.30.jar /usr/share/dependency-check/lib/


# Define the final image
FROM openjdk:23-jdk-slim-bullseye

# Copy dependency-check from the builder stage
COPY --from=builder /usr/share/dependency-check /usr/share/dependency-check

# Set environment variables
ENV JAVA_HOME=/usr/local/openjdk-23
ENV PATH=$PATH:$JAVA_HOME/bin

# Define the entrypoint and command
ENTRYPOINT ["/usr/share/dependency-check/bin/dependency-check.sh"]
