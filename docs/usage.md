# Usage

pgen provides a set of commands for creating, registering, executing, and managing templates.

## Available Commands

| Command | Description |
|---|---|
| `process <template>` | Process a template directly from the specified path. |
| `init <template>` | Register a template for execution by name. |
| `reinit` | Delete the existing storage and create a new one. |
| `list` | List all registered templates. |
| `remove <template-name>` | Remove a template from the storage by name. |
| `apply <template-name>` | Execute a registered template by name. |

## Processing a Template

The `process` command executes a template directly from the specified path without requiring it to be registered in the local storage.

```bash
pgen process ./templates/my-template.json
```

## Registering a Template

The `init` command registers a template in the local storage, making it available for execution by name.

```bash
pgen init ./templates/my-template.json
```

## Listing Templates

To display all registered templates, use the `list` command:

```bash
pgen list
```

## Applying a Template

The `apply` command executes a previously registered template by its name.

```bash
pgen apply my-template
```

By default, the generated files are placed in the current working directory.

You can specify a different target directory using the `--target` or `-t` option:

```bash
pgen apply my-template --target ./my-project
```

## Removing a Template

To remove a registered template from the local storage, use:

```bash
pgen remove my-template
```

## Reinitializing Storage

The `reinit` command deletes the existing local storage and creates a new one.

```bash
pgen reinit
```

**Warning:** Reinitializing storage removes all previously registered templates.

## Command Help

To display the available commands and options, run:

```bash
pgen --help
```

For information about a specific command, use:

```bash
pgen apply --help
```
