
output "aks_client_certificate" {
  description = "The client certificate of the AKS cluster"
  value       = module.aks_cluster.client_certificate
  sensitive   = true
}

output "dev_aks_config" {
  description = "The dev aks configuration"
  value       = module.aks_cluster.kube_config
  sensitive   = true
}
# output "test_aks_config" {
#   description = "The test aks configuration"
#   value       = module.aks_test_cluster.kube_config
#   sensitive   = true
# }
output "prod_aks_config" {
  description = "The prod aks configuration"
  value       = module.aks_prod_cluster.kube_config
  sensitive   = true
}



output "ubuntu-tools-id" {
  value     = module.ubuntu-tools.azurerm_linux_virtual_machine_ubuntu-tools-id
  sensitive = true
}

output "ubuntu-tools-public-ip" {
  value     = module.ubuntu-tools.public_ip_address.ip_address
  sensitive = true
}

output "code-id" {
  value     = module.code.azurerm_linux_virtual_machine_vm-id
  sensitive = true
}

output "code-public-ip" {
  value     = module.code.public_ip_address.ip_address
  sensitive = true
}
