output "azurerm_linux_virtual_machine_ubuntu-tools-id" {
  value = azurerm_linux_virtual_machine.ubuntu-tools.id
}
output "public_ip_address" {
  value       = azurerm_public_ip.ubuntu-tools-ip
  description = "The public IP address of the resource"
}
