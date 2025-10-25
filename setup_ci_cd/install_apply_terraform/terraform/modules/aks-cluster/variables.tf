variable "resource_group_location" {
  type        = string
  description = "Location of the resource group."
  default     = "east us"
}

variable "resource_group_name_prefix" {
  type        = string
  description = "Prefix of the resource group name that's combined with a random ID so name is unique in your Azure subscription."
  default     = "disertatie"
}

variable "name" {
  type        = string
  description = "The username for the local account that will be created on the new VM."
  default     = "aks-cluster"
}

variable "dns_prefix" {
  type    = string
  default = "dns-aks"
}
variable "node_pool" {
  type    = string
  default = "nodepool"
}
variable "vm_size" {
  type    = string
  default = "Standard_D2_v3"
}

variable "node_count" {
  type    = string
  default = "2"
}

variable "storage_size" {
  type    = string
  default = "30"
}
