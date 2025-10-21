#!/bin/bash

# Task Manager - Start Backend and Frontend
# This script starts both the ASP.NET Core API and Angular frontend

echo "========================================="
echo "  Task Manager - Starting Application"
echo "========================================="

# Colors for output
GREEN='\033[0;32m'
BLUE='\033[0;34m'
RED='\033[0;31m'
NC='\033[0m' # No Color

# Get the directory where the script is located
SCRIPT_DIR="$( cd "$( dirname "${BASH_SOURCE[0]}" )" && pwd )"

# Set paths
API_DIR="$SCRIPT_DIR/TaskManager.Api"
WEB_DIR="$SCRIPT_DIR/TaskManager.Web"
MCP_DIR="$SCRIPT_DIR/TaskManager.McpServer"

# Function to cleanup background processes on exit
cleanup() {
    echo -e "\n${RED}Stopping all services...${NC}"
    kill $API_PID $WEB_PID $MCP_PID 2>/dev/null
    wait $API_PID $WEB_PID $MCP_PID 2>/dev/null
    echo -e "${GREEN}All services stopped.${NC}"
    exit 0
}

# Trap Ctrl+C and call cleanup
trap cleanup INT TERM

# Check if directories exist
if [ ! -d "$API_DIR" ]; then
    echo -e "${RED}Error: API directory not found at $API_DIR${NC}"
    exit 1
fi

if [ ! -d "$WEB_DIR" ]; then
    echo -e "${RED}Error: Web directory not found at $WEB_DIR${NC}"
    exit 1
fi

if [ ! -d "$MCP_DIR" ]; then
    echo -e "${RED}Error: MCP Server directory not found at $MCP_DIR${NC}"
    exit 1
fi

# Start MCP Server
echo -e "\n${BLUE}Starting MCP Server...${NC}"
cd "$MCP_DIR"
dotnet run > mcp.log 2>&1 &
MCP_PID=$!
echo -e "${GREEN}✓ MCP Server started (PID: $MCP_PID)${NC}"
echo -e "  Logs: $MCP_DIR/mcp.log"

# Wait a moment for MCP Server to start
sleep 2

# Start ASP.NET Core API
echo -e "\n${BLUE}Starting ASP.NET Core API...${NC}"
cd "$API_DIR"
dotnet run --urls "http://localhost:5150" > api.log 2>&1 &
API_PID=$!
echo -e "${GREEN}✓ API started (PID: $API_PID) at http://localhost:5150${NC}"
echo -e "  Logs: $API_DIR/api.log"

# Wait a moment for API to start
sleep 3

# Start Angular Frontend
echo -e "\n${BLUE}Starting Angular Frontend...${NC}"
cd "$WEB_DIR"
npm start > web.log 2>&1 &
WEB_PID=$!
echo -e "${GREEN}✓ Frontend started (PID: $WEB_PID)${NC}"
echo -e "  Logs: $WEB_DIR/web.log"

# Display status
echo -e "\n========================================="
echo -e "${GREEN}  Application Started Successfully!${NC}"
echo -e "========================================="
echo -e "MCP Server:   ${BLUE}stdio (PID: $MCP_PID)${NC}"
echo -e "Backend API:  ${BLUE}http://localhost:5150${NC}"
echo -e "Frontend Web: ${BLUE}http://localhost:4200${NC}"
echo -e ""
echo -e "API Swagger:  ${BLUE}http://localhost:5150/swagger${NC}"
echo -e "MCP Tools:    ${BLUE}http://localhost:5150/api/mcp/tools${NC}"
echo -e ""
echo -e "Press ${RED}Ctrl+C${NC} to stop all services"
echo -e "========================================="

# Wait for all processes
wait $MCP_PID $API_PID $WEB_PID
