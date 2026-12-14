output "resource_group_name" {
  value = module.platform.resource_group_name
}

output "resource_group_location" {
  value = var.location
}

output "vnet_name" {
  value = module.platform.vnet_name
}

output "vnet_id" {
  value = module.platform.vnet_id
}

output "vnet_address_space" {
  value = var.vnet_address_space
}

output "aks_subnet_id" {
  value = module.platform.aks_subnet_id
}

output "management_subnet_id" {
  value = module.platform.management_subnet_id
}

output "container_registry_name" {
  value = module.platform.container_registry_name
}

output "container_registry_login_server" {
  value = module.platform.container_registry_login_server
}

output "container_registry_id" {
  value = module.platform.container_registry_id
}