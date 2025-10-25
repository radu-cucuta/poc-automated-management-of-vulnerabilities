
resource "azurerm_kubernetes_cluster" "aks-cluster" {
  name                = var.name
  location            = var.resource_group_location
  resource_group_name = var.resource_group_name_prefix
  dns_prefix          = var.dns_prefix

  default_node_pool {
    name            = var.node_pool
    node_count      = var.node_count
    vm_size         = var.vm_size
    os_disk_size_gb = var.storage_size

  }

  identity {
    type = "SystemAssigned"
  }
}
