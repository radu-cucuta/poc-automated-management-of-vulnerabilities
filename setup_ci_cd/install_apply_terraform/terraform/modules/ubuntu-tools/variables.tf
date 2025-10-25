variable "resource_group_location" {
  type        = string
  description = "Location of the resource group."
  default     = "australia central"
}

variable "resource_group_name_prefix" {
  type        = string
  description = "Prefix of the resource group name that's combined with a random ID so name is unique in your Azure subscription."
  default     = "disertatie"
}

variable "username" {
  type        = string
  description = "The username for the local account that will be created on the new VM."
  default     = "ubuntu-tools"
}

variable "machine_name" {
  type    = string
  default = "ubuntu-tools-ip"
}
variable "disk_size" {
  type    = string
  default = "128"
}

variable "vm_size" {
  type    = string
  default = "Standard_E4s_v5"
}

variable "vnet_name" {
  type    = string
  default = "vnet-tools"
}
variable "vnet_address_space" {
  type    = string
  default = "10.0.0.0/16"
}

variable "subnet_name" {
  type    = string
  default = "subnet-tools"
}
variable "subnet_prefix" {
  type    = string
  default = "10.0.2.0/24"
}

variable "vm_ip" {
  type    = string
  default = "10.0.2.4"
}

variable "nic_name" {
  type    = string
  default = "ubuntu-tools-nic"
}
variable "nsg_name" {
  type    = string
  default = "tools-nsg"
}

