module "aks_cluster" {
  source = "./modules/aks-cluster"
  name   = var.name_aks_cluster
  # resource_group_location            = var.location
  # resource_group_name = var.resource_group_name
  # dns_prefix          = var.dns_prefix
  # node_pool           = var.node_pool
  # node_count          = var.node_count
  # vm_size             = var.vm_size
  # os_disk_size_gb     = var.os_disk_size_gb
}

# module "aks_test_cluster" {
#   source                  = "./modules/aks-cluster"
#   name                    = var.name_aks_test_cluster
#   resource_group_location = "poland central"
#   # resource_group_name = var.resource_group_name
#   # dns_prefix          = var.dns_prefix
#   # node_pool           = var.node_pool
#   # node_count          = var.node_count
#   # vm_size             = var.vm_size
#   # os_disk_size_gb     = var.os_disk_size_gb
# }

module "aks_prod_cluster" {
  source                  = "./modules/aks-cluster"
  name                    = var.name_aks_prod_cluster
  resource_group_location = "spain central"
  # resource_group_name = var.resource_group_name
  # dns_prefix          = var.dns_prefix
  # node_pool           = var.node_pool
  # node_count          = var.node_count
  # vm_size             = var.vm_size
  # os_disk_size_gb     = var.os_disk_size_gb
}

# module "aks_management_cluster" {
#   source = "./modules/aks-cluster"
#   name   = var.name_aks_cluster_management
#   location            = var.location
#   # resource_group_name = var.resource_group_name
#   # dns_prefix          = var.dns_prefix
#   # node_pool           = var.node_pool
#   # node_count          = var.node_count
#   # vm_size             = var.vm_size
#   # os_disk_size_gb     = var.os_disk_size_gb
# }

module "ubuntu-tools" {
  source       = "./modules/ubuntu-tools"
  machine_name = var.ubuntu_tools_name
}

module "code" {
  source       = "./modules/vm"
  machine_name = var.vm_code_name
}

