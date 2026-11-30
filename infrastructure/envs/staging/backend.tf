terraform {
  required_version = ">= 1.10"
  required_providers {
    aws = { source = "hashicorp/aws", version = "~> 6.0" }
    random = { source = "hashicorp/random", version = "~>3.7"}
  }
  backend "s3" {
    key          = "staging/terraform.tfstate"
    region       = "us-west-2"
    use_lockfile = true
    # Pass the state bucket at init time:
    # terraform init -backend-config="bucket=acme-tfstate-ACCOUNT_ID"
  }
}