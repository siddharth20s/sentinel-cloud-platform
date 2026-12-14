locals {
  resource_group_name    = "rg-${var.project_name}-${var.environment}"
  vnet_name              = "vnet-${var.project_name}-${var.environment}"
  aks_subnet_name        = "snet-aks-${var.environment}"
  management_subnet_name = "snet-management-${var.environment}"
  container_registry_name = "acrsentineldev"
  

  common_tags = {
    project     = upper(var.project_name)
    environment = var.environment == "dev" ? "development" : var.environment
    managed_by  = "terraform"
  }
}