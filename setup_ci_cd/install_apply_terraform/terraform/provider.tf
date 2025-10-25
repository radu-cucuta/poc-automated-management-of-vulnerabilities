

terraform {
  required_providers {
    azurerm = {
      version = "~> 3.117.0"
    }
    ansible = {
      source  = "ansible/ansible"
      version = ">= 1.0.0"
    }
  }
}
provider "azurerm" {
  features {}
}


