module "platform" {
  source = "../../modules/platform"

  resource_group_name = local.resource_group_name
  location            = var.location

  vnet_name          = local.vnet_name
  vnet_address_space = var.vnet_address_space

  aks_subnet_name   = local.aks_subnet_name
  aks_subnet_prefix = var.aks_subnet_prefix

  management_subnet_name   = local.management_subnet_name
  management_subnet_prefix = var.management_subnet_prefix

  container_registry_name = local.container_registry_name
  

  tags = local.common_tags
}