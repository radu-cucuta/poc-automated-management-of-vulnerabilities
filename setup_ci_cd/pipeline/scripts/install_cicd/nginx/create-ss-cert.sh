
# Create a directory for SSL if it doesn't exist
mkdir -p ./install_cicd/nginx/ssl

# Generate a self-signed certificate
openssl req -x509 -nodes -days 365 -newkey rsa:4096 \
  -keyout ./install_cicd/nginx/ssl/nginx.key \
  -out ./install_cicd/nginx/ssl/nginx.crt \
  -subj "/C=US/ST=State/L=City/O=Company/OU=Department/CN=cicd"
