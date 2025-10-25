variable "resource_group_location" {
  type        = string
  description = "Location of the resource group."
  default     = "mexico central"
}

variable "resource_group_name_prefix" {
  type        = string
  description = "Prefix of the resource group name that's combined with a random ID so name is unique in your Azure subscription."
  default     = "disertatie"
}

variable "username" {
  type        = string
  description = "The username for the local account that will be created on the new VM."
  default     = "code"
}

variable "machine_name" {
  type    = string
  default = "code"
}
variable "disk_size" {
  type    = string
  default = "32"
}

variable "vm_size" {
  type    = string
  default = "Standard_D2s_v3"
}

variable "vnet_name" {
  type    = string
  default = "vnet-code"
}


variable "vnet_address_space" {
  type    = string
  default = "10.0.0.0/16"
}

variable "subnet_name" {
  type    = string
  default = "subnet-code"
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
  default = "code-nic"
}
variable "nsg_name" {
  type    = string
  default = "code-nsg"
}

