#!/bin/bash

# --- Configuration ---
# Path to the executable (assuming this script is in the same directory)
TOOL_PATH="./ps3gud"
DB_PATH="./db.json" # Path to your database file

# Function to search the database
search_db() {
    local SEARCH_TERM=$1
    echo "Searching database for name containing: '$SEARCH_TERM'..."

    # Using jq to perform the search, group by name, collect unique IDs, and format the output.
    # .[] | select filters entries by name (case-insensitive)
    # group_by(.name) groups all matching entries together
    # map(.[0].name) gets the common name for the group
    # map(.id) | unique | join(", ") collects and formats the unique IDs
    jq --arg term "$SEARCH_TERM" '
        .[] |
        select(.name | ascii_downcase | contains($term)) |
        {name: .name, id: .id}
    ' "$DB_PATH" |

    # --- Post-Processing with a second jq step (more reliable than awk) ---
    # This step is critical for grouping the results by game name and listing the unique IDs.
    jq -s '
        group_by(.name) |
        map({
            name: (.[0].name),
            ids: (map(.id) | unique | join(", "))
        }) |
        .[] |
        "  -> \(.name) [IDs: \(.ids)]"
    ' | sort
}

# --- Main Launcher Logic ---

echo "PS3 Game Update Downloader Launcher"
echo "-----------------------------------"

# 1. Prompt for action
echo "A. Search by Game Name (Find ID)"
echo "B. Enter Game ID Directly (Run Downloader)"
read -p "Choose an option (A/B): " ACTION

GAME_ID=""

if [[ "$ACTION" =~ ^[Aa]$ ]]; then
    read -p "Enter partial or full Game Name (e.g., GTA): " SEARCH_TERM

    if [ -n "$SEARCH_TERM" ]; then
        # Convert search term to lowercase for case-insensitive search with jq
        LOWER_TERM=$(echo "$SEARCH_TERM" | tr '[:upper:]' '[:lower:]')

        echo ""
        search_db "$LOWER_TERM"
        echo "-----------------------------------"
    fi

    read -p "Enter the specific Game ID you want to use now: " GAME_ID

elif [[ "$ACTION" =~ ^[Bb]$ ]]; then
    read -p "Enter the PS3 Game ID (e.g., NPUA80073): " GAME_ID
else
    echo "Invalid option. Exiting."
    exit 1
fi

# Check if a valid ID was provided
if [ -z "$GAME_ID" ]; then
    echo "Game ID cannot be empty. Exiting."
    exit 1
fi

# 2. Prompt for Selection Mode
read -p "Use Selective Download Mode (-s)? (y/N): " SELECT_MODE_INPUT
SELECT_MODE_INPUT=${SELECT_MODE_INPUT:-N}

# --- Construct and Execute Command ---
COMMAND="$TOOL_PATH -i $GAME_ID"

if [[ "$SELECT_MODE_INPUT" =~ ^[Yy]$ ]]; then
    COMMAND="$COMMAND -s"
    echo "Running ID $GAME_ID in Selective Mode..."
else
    echo "Running ID $GAME_ID in Automatic Mode..."
fi

echo "----------------------------------------------------"
$COMMAND
