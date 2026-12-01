use crate::{
    grouped_number::{Frequency, get_numbers_by_frequency},
    input::read_numbers,
};

pub fn print_day1_part1_result() {
    let result: i32 = get_numbers_by_frequency(&read_numbers("day1.txt"), 3, Frequency::Most)
        .iter()
        .product();
    println!("Result: {}", result);
}

pub fn print_day1_part2_result() {
    let result: i32 = get_numbers_by_frequency(&read_numbers("day1.txt"), 3, Frequency::Least)
        .iter()
        .product();
    println!("Result: {}", result);
}

#[cfg(test)]
mod tests {
    use crate::grouped_number::{Frequency, get_numbers_by_frequency};

    const TEST_NUMBERS: [i32; 21] = [
        57, 57, 55, 57, 76, 78, 57, 45, 43, 78, 43, 76, 43, 78, 57, 45, 57, 76, 43, 43, 76,
    ];

    #[test]
    fn correctly_grabs_most_common_top3_numbers() {
        let mut result = get_numbers_by_frequency(&TEST_NUMBERS, 3, Frequency::Most);
        result.sort_unstable_by(|a, b| b.cmp(a));
        assert_eq!(result, vec![76, 57, 43]);
    }

    #[test]
    fn correctly_grabs_least_common_top3_numbers() {
        let mut result = get_numbers_by_frequency(&TEST_NUMBERS, 3, Frequency::Least);
        result.sort_unstable_by(|a, b| b.cmp(a));
        assert_eq!(result, vec![78, 55, 45]);
    }
}
