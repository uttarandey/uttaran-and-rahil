# Uttaran and Rahil

Keep shared work in [project/](project/). Keep personal files outside this repository.
Only the files in commits you push are shared with the other collaborator.

## First setup

Once you accept the GitHub invitation, open a terminal in a folder where you want
to keep your copy. Run these commands once. Skip cloning if you already have a copy.

```sh
git clone https://github.com/uttarandey/uttaran-and-rahil.git
cd uttaran-and-rahil
```

To hide your personal email in commits, find your own no-reply address in
[GitHub email settings](https://github.com/settings/emails). In this repository,
run `git config --local user.email "YOUR_GITHUB_NOREPLY_ADDRESS"` after replacing
the placeholder. Check with `git config --local user.email`.

## Practice sharing a change

From the repository folder, start with a clean working tree. Each person should
pick a different branch name. For example, Rahil could use `rahil-first-edit`.

```sh
git switch main
git pull --ff-only
git switch -c rahil-first-edit
```

Edit the task list in [project/README.md](project/README.md) and save. Then run:

```sh
git status --short
git add -- project/README.md
git diff --cached --name-only
git diff --cached
```

Read the list and the changes. If you see anything private, stop.
Use `git restore --staged -- path/to/file` to unstage a file while keeping it on disk.
When the staged changes are ready, run:

```sh
git commit -m "Add a project task"
git push -u origin HEAD
```

Open the repository on GitHub and create a pull request into main. Ask your
teammate to review it. After merging, both of you can switch to main and pull
again before starting the next task.

## Before sharing

- Add only the paths you mean to share. Check files for passwords, personal data
  and API keys. Review images and other binary files separately.
- The ignore rules skip new files outside project/ by default, plus common local
  settings, secrets, archives, personal documents and media inside it.
- If a needed file is ignored, run `git check-ignore -v -- path/to/file` and
  review the matching rule together. Avoid force-adding files.
- Ignore rules cannot detect every secret or hide files already tracked by Git.
  Deleting a file in a later commit leaves earlier copies in the history.
