# Try the API with Postman

The collection in [`postman/notes-service.postman_collection.json`](../postman/notes-service.postman_collection.json) walks through the main behavior of the service. Each request checks its own result.

## Sample users

| User | Team |
|---|---|
| alice | 1 |
| bob | 1 |
| carol | 2 |

## Setup

You need the .NET 10 SDK and Postman.

### 1. Start the service

From the repo root:

```
cd src/NotesService
dotnet user-jwts create --name alice -o token
dotnet run --launch-profile http
```

The first token sets up the local signing key, so create it before starting the service. The service runs at `http://localhost:5213`. Leave this window open.

### 2. Import the collection

In Postman, click **Import** and choose `postman/notes-service.postman_collection.json`.

### 3. Add the tokens

The service doesn't issue tokens itself, so these come from the .NET SDK's development tool. You need one for each user.

1. Open a second terminal in `src/NotesService` and create Alice's token. In PowerShell on Windows, this copies it to your clipboard:

   ```powershell
   dotnet user-jwts create --name alice -o token | Set-Clipboard
   ```

   In any other terminal, leave off `| Set-Clipboard` and copy the token it prints.

2. In Postman's left sidebar, click the collection name, **notes-service** (not one of the requests), and open the **Variables** tab.
3. Paste the token into the **Value** column of the `aliceToken` row. If your version of Postman shows "Initial value" and "Current value", use **Current value**.
4. Repeat for the other two users:

   | Command | Variable |
   |---|---|
   | `dotnet user-jwts create --name bob -o token` | `bobToken` |
   | `dotnet user-jwts create --name carol -o token` | `carolToken` |

5. Save with **Ctrl+S** (**Cmd+S** on a Mac).

Leave `noteId` empty. Request 03 fills it in.

### 4. Run it

Click **...** next to the collection name, choose **Run**, and keep the requests in order. All 18 requests run, and all 25 checks should pass.

## What it shows

| Requests | Behavior |
|---|---|
| 01–02 | A request without a token gets 401. Someone outside the team gets 404. |
| 03–05 | Alice creates a draft and can read it. A blank title gets 400. |
| 06–08 | Bob can't see Alice's draft directly, in the team's list, or by searching. |
| 09–12 | Alice publishes the note. Bob can now read it, see it in the list, and find it by searching. |
| 13–14 | Bob can't edit or delete Alice's note (403). |
| 15–16 | Alice unpublishes the note, and Bob can't see it again. |
| 17–18 | Alice deletes the note, and it's gone. |

## Troubleshooting

- **Almost every request gets 401:** check that each token is in the right row and saved. If the service was already running when you created your first token, restart it with `dotnet run` (without `--no-build`).
- **Postman can't connect:** the service isn't running, or `baseUrl` doesn't match the address it printed.
- **Start with an empty database:** stop the service and delete `src/NotesService/notes.db`.
