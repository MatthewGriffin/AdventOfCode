use std::fs;
use std::path::PathBuf;

/// Puzzle inputs live in 2026/input (gitignored), two folders above this crate.
fn input_path(file_name: &str) -> PathBuf {
    PathBuf::from(env!("CARGO_MANIFEST_DIR"))
        .join("../../input")
        .join(file_name)
}

/// Reads a file with one whole number per line.
pub fn read_numbers(file_name: &str) -> Vec<i32> {
    let path = input_path(file_name);
    let text = fs::read_to_string(&path).unwrap_or_else(|_| {
        panic!(
            "Puzzle input not found at {}. Save your input as 2026/input/{file_name}.",
            path.display()
        )
    });

    text.lines()
        .map(str::trim)
        .filter(|line| !line.is_empty())
        .map(|line| line.parse().expect("each line should be a whole number"))
        .collect()
}
