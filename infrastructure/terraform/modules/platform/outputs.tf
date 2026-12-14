output "resource_group_name" {
  value = azurerm_resource_group.sentinel.name
}

output "vnet_name" {
  value = azurerm_virtual_network.sentinel.name
}

output "vnet_id" {
  value = azurerm_virtual_network.sentinel.id
}

output "aks_subnet_id" {
  value = azurerm_subnet.aks.id
}

output "management_subnet_id" {
  value = azurerm_subnet.management.id
}

output "container_registry_name" {
  value = azurerm_container_registry.sentinel.name
}

output "container_registry_login_server" {
  value = azurerm_container_registry.sentinel.login_server
}

output "container_registry_id" {
  value = azurerm_container_registry.sentinel.id
}