moved {
  from = azurerm_resource_group.sentinel
  to   = module.platform.azurerm_resource_group.sentinel
}

moved {
  from = azurerm_virtual_network.sentinel
  to   = module.platform.azurerm_virtual_network.sentinel
}

moved {
  from = azurerm_subnet.aks
  to   = module.platform.azurerm_subnet.aks
}

moved {
  from = azurerm_subnet.management
  to   = module.platform.azurerm_subnet.management
}