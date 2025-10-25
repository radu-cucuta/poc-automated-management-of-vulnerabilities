output "azurerm_linux_virtual_machine_vm-id" {
  value = azurerm_linux_virtual_machine.vm.id
}
output "public_ip_address" {
  value       = azurerm_public_ip.vm-ip
  description = "The public IP address of the resource"
}
