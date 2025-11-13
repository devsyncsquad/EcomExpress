/**
 * Utility function to get the API base URL from environment variables
 * Ensures consistent base URL usage across the application
 */
export const getApiBaseUrl = (): string => {
  const envUrl = import.meta.env.VITE_API_BASE_URL;
  
  // Check if envUrl is undefined, null, empty string, or the string "undefined"
  if (!envUrl || envUrl === 'undefined' || envUrl.trim() === '') {
    throw new Error(
      'VITE_API_BASE_URL is not set in environment variables. Please create a .env file in the EcomWeb directory with: VITE_API_BASE_URL=https://localhost:7201/api'
    );
  }
  
  // Remove any surrounding quotes (single or double) and trim whitespace
  let cleanedUrl = envUrl.trim();
  
  // Remove quotes if they wrap the entire string
  if (
    (cleanedUrl.startsWith('"') && cleanedUrl.endsWith('"')) ||
    (cleanedUrl.startsWith("'") && cleanedUrl.endsWith("'"))
  ) {
    cleanedUrl = cleanedUrl.slice(1, -1).trim();
  }
  
  // Remove trailing semicolon if present
  if (cleanedUrl.endsWith(';')) {
    cleanedUrl = cleanedUrl.slice(0, -1).trim();
  }
  
  // Validate it's a proper URL format
  if (!cleanedUrl.startsWith('http://') && !cleanedUrl.startsWith('https://')) {
    throw new Error(
      `Invalid VITE_API_BASE_URL format: "${cleanedUrl}". It must start with http:// or https://`
    );
  }
  
  return cleanedUrl;
};

