# Use an official Golang image as the base
FROM golang:1.23 AS builder

# Install Node.js and npm
RUN curl -fsSL https://deb.nodesource.com/setup_20.x | bash - && \
    apt-get install -y nodejs && \
    node -v && npm -v

# Set up a working directory
WORKDIR /app

COPY . .
# Default command (change as needed)

# Step 1: Build trivy-dashboard (Node.js)
WORKDIR /app/trivy-dashboard
RUN npm install naive-ui axios
RUN npm install && npm run build

# Step 2: Build go-server (Go)
WORKDIR /app/go-server
RUN go build

EXPOSE 8080
# Step 3: Start go-server
CMD go run main.go
