#!/bin/bash

# Task Manager MCP Server Startup Script

# Navigate to the MCP server directory
cd "$(dirname "$0")/TaskManager.McpServer"

# Run the MCP server
exec dotnet run --project TaskManager.McpServer.csproj
