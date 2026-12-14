variable "project_name" {
  description = "Name of the platform"
  type        = string
  default     = "sentinel"
}

variable "environment" {
  description = "Deployment environment"
  type        = string
  default     = "dev"
}

variable "location" {
  description = "Azure region"
  type        = string
  default     = "eastus"
}

variable "vnet_address_space" {
  description = "Address space for the virtual network"
  type        = list(string)
  default     = ["10.20.0.0/16"]
}

variable "aks_subnet_prefix" {
  description = "Address range for the AKS subnet"
  type        = list(string)
  default     = ["10.20.1.0/24"]
}

variable "management_subnet_prefix" {
  description = "Address range for the management subnet"
  type        = list(string)
  default     = ["10.20.2.0/24"]
}