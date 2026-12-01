mod day1;
mod grouped_number;
mod input;

use day1::print_day1_part1_result;
use day1::print_day1_part2_result;

fn main() {
    print_day1_part1_result();
    print_day1_part2_result();

    println!("Press Enter to exit...");
    let mut line = String::new();
    std::io::stdin().read_line(&mut line).unwrap();
}
