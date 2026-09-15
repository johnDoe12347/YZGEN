<?php

namespace App\Exports;

use Illuminate\Support\Collection;
use Maatwebsite\Excel\Concerns\FromCollection;
use Maatwebsite\Excel\Concerns\WithHeadings;
use Maatwebsite\Excel\Concerns\WithMapping;
use Maatwebsite\Excel\Concerns\ShouldAutoSize;
use Maatwebsite\Excel\Concerns\WithStyles;
use PhpOffice\PhpSpreadsheet\Worksheet\Worksheet;

class AssetReportExport implements
    FromCollection,
    WithHeadings,
    WithMapping,
    ShouldAutoSize,
    WithStyles
{
    protected Collection $headers;

    public function __construct(Collection $headers)
    {
        $this->headers = $headers;
    }

    /**
     * Data
     */
    public function collection()
    {
        return $this->headers;
    }

    /**
     * Excel Header
     */
    public function headings(): array
    {
        return [
            '#',
            'Asset Header Name',
            'Asset Name',
            'Class',
            'Section',
            'Asset Type',
            'Count',
            'Cost',
            'Purchase Date',
            'Status',
            'Remarks',
            'Total Cost',
        ];
    }

    /**
     * Excel Row
     */
    public function map($item): array
    {
        $count = $item->number_of_count ?? 0;
        $cost = $item->asset_cost ?? 0;

        return [
            $this->headers->search($item) + 1,

            $item->header->asset_header_name ?? '-',

            $item->asset->asset_name ?? '-',

            $item->header->class->class_name ?? '-',

            $item->header->section->section_name ?? '-',

            $item->asset->asset_type ?? '-',

            $count,

            $cost,

            $item->purchased_date
                ? \Carbon\Carbon::parse($item->purchased_date)->format('d/m/Y')
                : '-',

            $item->asset_status ?? '-',

            $item->remarks ?? '-',

            $cost * $count,
        ];
    }

    /**
     * Style Excel Header
     */
    public function styles(Worksheet $sheet)
    {
        return [
            1 => [
                'font' => [
                    'bold' => true,
                ],
            ],
        ];
    }
}