resource "azurerm_resource_group" "sentinel" {
  name     = var.resource_group_name
  location = var.location
  tags     = var.tags
}

resource "azurerm_virtual_network" "sentinel" {
  name                = var.vnet_name
  location            = azurerm_resource_group.sentinel.location
  resource_group_name = azurerm_resource_group.sentinel.name
  address_space       = var.vnet_address_space
  tags                = var.tags
}

resource "azurerm_subnet" "aks" {
  name                 = var.aks_subnet_name
  resource_group_name  = azurerm_resource_group.sentinel.name
  virtual_network_name = azurerm_virtual_network.sentinel.name
  address_prefixes     = var.aks_subnet_prefix
}

resource "azurerm_subnet" "management" {
  name                 = var.management_subnet_name
  resource_group_name  = azurerm_resource_group.sentinel.name
  virtual_network_name = azurerm_virtual_network.sentinel.name
  address_prefixes     = var.management_subnet_prefix
}

resource "azurerm_container_registry" "sentinel" {
  name                = var.container_registry_name
  resource_group_name = azurerm_resource_group.sentinel.name
  location            = azurerm_resource_group.sentinel.location
  sku                 = var.container_registry_sku
  admin_enabled       = false

  tags = var.tags
}