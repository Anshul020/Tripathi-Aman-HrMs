import { Server } from "@modelcontextprotocol/sdk/server/index.js";
import { StdioServerTransport } from "@modelcontextprotocol/sdk/server/stdio.js";
import {
    CallToolRequestSchema,
    ListToolsRequestSchema,
} from "@modelcontextprotocol/sdk/types.js";
import { z } from "zod";
import axios from "axios";

const API_BASE_URL = "http://localhost:5000/api";

const server = new Server(
    {
        name: "hrims-mcp",
        version: "1.0.0",
    },
    {
        capabilities: {
            tools: {},
        },
    }
);

/**
 * List available tools.
 * Exposes methods to get employees and dashboard stats.
 */
server.setRequestHandler(ListToolsRequestSchema, async () => {
    return {
        tools: [
            {
                name: "get_employees",
                description: "Get a list of employees from HRIMS",
                inputSchema: {
                    type: "object",
                    properties: {
                        searchTerm: { type: "string" },
                        departmentId: { type: "number" },
                        status: { type: "string" },
                    },
                },
            },
            {
                name: "get_dashboard_stats",
                description: "Get HR management dashboard statistics",
                inputSchema: {
                    type: "object",
                    properties: {},
                },
            },
        ],
    };
});

/**
 * Handle tool calls.
 * Forwards requests to the C# Backend API.
 */
server.setRequestHandler(CallToolRequestSchema, async (request) => {
    const { name, arguments: args } = request.params;

    try {
        if (name === "get_employees") {
            const response = await axios.get(`${API_BASE_URL}/employees`, { params: args });
            return { content: [{ type: "text", text: JSON.stringify(response.data, null, 2) }] };
        }

        if (name === "get_dashboard_stats") {
            const response = await axios.get(`${API_BASE_URL}/analytics/dashboard`);
            return { content: [{ type: "text", text: JSON.stringify(response.data, null, 2) }] };
        }

        throw new Error(`Tool not found: ${name}`);
    } catch (error: any) {
        return {
            content: [{ type: "text", text: `Error: ${error.message}` }],
            isError: true,
        };
    }
});

async function runServer() {
    const transport = new StdioServerTransport();
    await server.connect(transport);
    console.error("HRIMS MCP Server running on stdio");
}

runServer().catch(console.error);
