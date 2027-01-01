# Commands

Run these from the project root while the project is open in the Unity Editor. If `unity status` doesn't list the project, tell me that compile checks and tests couldn't be run.
- Compile check: `unity command script recompile`, then `unity command script recompile_status` until it's 'completed' or 'up_to_date'. If it reports failed=true, read its "errors" array.
- Run EditMode tests: `unity command test run --mode editor`
- Check Console errors: `unity command console get --level error`