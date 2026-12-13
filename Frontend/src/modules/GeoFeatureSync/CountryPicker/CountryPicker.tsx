import { Select, createListCollection } from "@chakra-ui/react";

interface Props {
  countries: string[];
  selected?: string;
  onSelect: (country: string) => void;
}

export function CountryPicker({ countries, selected, onSelect }: Props) {
  const collection = createListCollection({
    items: countries.map((country) => ({ value: country, label: country })),
  });

  return (
    <Select.Root
      collection={collection}
      value={selected ? [selected] : []}
      onValueChange={({ value }) => value[0] && onSelect(value[0])}
      width={"64"}
    >
      <Select.HiddenSelect />
      <Select.Control>
        <Select.Trigger>
          <Select.ValueText placeholder={"Select a country…"} />
        </Select.Trigger>
        <Select.IndicatorGroup>
          <Select.Indicator />
        </Select.IndicatorGroup>
      </Select.Control>
      <Select.Positioner>
        <Select.Content>
          {collection.items.map((item) => (
            <Select.Item item={item} key={item.value}>
              {item.label}
              <Select.ItemIndicator />
            </Select.Item>
          ))}
        </Select.Content>
      </Select.Positioner>
    </Select.Root>
  );
}
