use itertools::Itertools;
use std::cmp::Reverse;

#[derive(Debug)]
pub struct GroupedNumber<T> {
    pub value: T,
    pub count: usize,
}

pub fn group_numbers(numbers: &[i32]) -> Vec<GroupedNumber<i32>> {
    numbers
        .iter()
        .counts()
        .into_iter()
        .map(|(&value, count)| GroupedNumber { value, count })
        .collect()
}

pub enum Frequency {
    Most,
    Least,
}

pub fn get_numbers_by_frequency(numbers: &[i32], take: usize, frequency: Frequency) -> Vec<i32> {
    let mut grouped_numbers = group_numbers(numbers);

    match frequency {
        Frequency::Most => grouped_numbers.sort_by_key(|gn| (Reverse(gn.count), gn.value)), // OrderByDescending
        Frequency::Least => grouped_numbers.sort_by_key(|gn| (gn.count, gn.value)), // OrderBy
    }

    // take sets how many values come back
    grouped_numbers
        .iter()
        .take(take)
        .map(|gn| gn.value)
        .collect()
}

#[cfg(test)]
mod tests {
    use super::*;

    // 9 appears three times; 1-4 each appear twice, listed in reverse so input order can't decide ties.
    const TIED_NUMBERS: [i32; 11] = [4, 4, 3, 3, 2, 2, 1, 1, 9, 9, 9];

    #[test]
    fn most_frequent_breaks_ties_by_smallest_value() {
        let result = get_numbers_by_frequency(&TIED_NUMBERS, 3, Frequency::Most);
        assert_eq!(result, vec![9, 1, 2]);
    }

    #[test]
    fn least_frequent_breaks_ties_by_smallest_value() {
        let result = get_numbers_by_frequency(&TIED_NUMBERS, 3, Frequency::Least);
        assert_eq!(result, vec![1, 2, 3]);
    }
}
