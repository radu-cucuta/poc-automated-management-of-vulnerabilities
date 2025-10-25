
resource "azurerm_public_ip" "ubuntu-tools-ip" {
  name                    = var.machine_name
  location                = var.resource_group_location
  resource_group_name     = var.resource_group_name_prefix
  allocation_method       = "Static" # You can also use "Dynamic" if you want the IP to be dynamic
  idle_timeout_in_minutes = 4
  sku                     = "Basic" # Or "Standard" if needed
}

resource "azurerm_virtual_network" "tools-vnet" {
  name                = var.vnet_name
  address_space       = [var.vnet_address_space]
  location            = var.resource_group_location    #azurerm_resource_group.test.location
  resource_group_name = var.resource_group_name_prefix #azurerm_resource_group.test.name
}

resource "azurerm_subnet" "tools-subnet" {
  name                 = var.subnet_name
  resource_group_name  = var.resource_group_name_prefix
  virtual_network_name = azurerm_virtual_network.tools-vnet.name
  address_prefixes     = [var.subnet_prefix]
}



resource "azurerm_network_interface" "ubuntu-tools-nic" {
  name                = var.nic_name
  location            = var.resource_group_location
  resource_group_name = var.resource_group_name_prefix

  ip_configuration {
    name                          = "internal"
    private_ip_address_allocation = "Static"
    subnet_id                     = azurerm_subnet.tools-subnet.id
    private_ip_address            = var.vm_ip # Static IP Address

    public_ip_address_id = azurerm_public_ip.ubuntu-tools-ip.id

  }

}

resource "azurerm_linux_virtual_machine" "ubuntu-tools" {
  additional_capabilities {
    hibernation_enabled = "false"
    ultra_ssd_enabled   = "false"
  }

  admin_ssh_key {
    public_key = "ssh-rsa AAAAB3NzaC1yc2EAAAADAQABAAABgQCTshsHPaRrFnnaXcovrV9fxZ9HDqQClgWIulFRLDieqtCThdxHMmnJ3HQRziKAx7+MHDIzgmjNUAeB6hD0oHBlx0uP+B5SBB8EDKR07/jXlkwDIzEwgxJvk4fFV06fvNFv7ci6jIyvNUlR5h51fzp8Uu6Y3tM6ud26n+/EYe2UkDV0KtsPrNx+exlStUEgzvudE0MYsqcs0IGWt1n6KzON7x5/kYm95fHFURPgKuGhyTsK4nE1qTLXoe6EVa0UCMyC0p/YDOGVW718V0Snny4DM6Vc6AR7N1VmeKKBo8noCmQtmaO268u9+Q5/+bZRafjDzHJctwUq+QASCMeJEyRY+E3f4bZZ0pw8GtSZYMrWPnXuzoUxkvT/BaeaOTmIMsjQArBtVdk0YpXDXeU8Q9j+0CRt+nLpmnjIGHJRZ9PVFeHEHndKykyrfCoRNQPMhKquKd6iDCD/wGTkfXr6uROZ5uch1p/VM2tq47r0nEM2wElS/bE1C74G8QsFwHAeF3k= generated-by-azure"
    username   = var.username
  }

  admin_username                                         = var.username
  allow_extension_operations                             = "true"
  bypass_platform_safety_checks_on_user_schedule_enabled = "false"
  computer_name                                          = var.username
  disable_password_authentication                        = "true"
  disk_controller_type                                   = "SCSI"
  encryption_at_host_enabled                             = "false"
  extensions_time_budget                                 = "PT1H30M"

  identity {
    type = "SystemAssigned"
  }

  location      = var.resource_group_location
  max_bid_price = "-1"
  name          = var.username
  network_interface_ids = [
    azurerm_network_interface.ubuntu-tools-nic.id,
  ]
  os_disk {
    caching                   = "ReadWrite"
    disk_size_gb              = var.disk_size
    name                      = "${var.username}_a9ca31df9ae44ade87df116f32202179"
    storage_account_type      = "StandardSSD_LRS"
    write_accelerator_enabled = "false"
  }

  patch_assessment_mode = "ImageDefault"
  patch_mode            = "ImageDefault"
  #platform_fault_domain = "-1"
  priority            = "Regular"
  provision_vm_agent  = "true"
  resource_group_name = var.resource_group_name_prefix
  secure_boot_enabled = "true"
  size                = var.vm_size

  source_image_reference {
    offer     = "ubuntu-24_04-lts"
    publisher = "canonical"
    sku       = "server"
    version   = "latest"
  }

  vm_agent_platform_updates_enabled = "false"
  vtpm_enabled                      = "true"
  zone                              = null
}

