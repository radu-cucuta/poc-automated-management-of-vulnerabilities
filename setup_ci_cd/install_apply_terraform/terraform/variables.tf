
variable "name_aks_cluster" {
  type    = string
  default = "dev-cluster"
}
variable "name_aks_test_cluster" {
  type    = string
  default = "test-cluster"
}
variable "name_aks_prod_cluster" {
  type    = string
  default = "prod-cluster"
}
variable "name_aks_cluster_management" {
  type    = string
  default = "management-cluster"
}



variable "ubuntu_tools_name" {
  type    = string
  default = "ubuntu-tools"
}

variable "vm_code_name" {
  type    = string
  default = "code"
}
