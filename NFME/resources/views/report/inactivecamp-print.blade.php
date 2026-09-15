<!DOCTYPE html>
<html>

<head>
    <title>Inactive Camp Report</title>

    <style>
        body {
            font-family: Arial;
            font-size: 12px;
        }

        table {
            width: 100%;
            border-collapse: collapse;
        }

        table,
        th,
        td {
            border: 1px solid black;
        }

        th,
        td {
            padding: 6px;
            text-align: left;
        }

        th {
            background: #eee;
        }
    </style>
</head>

<body onload="window.print()">

    <h3 style="text-align:center">Inactive Camp Report</h3>

    <table>
        <thead>
            <tr>
                <th>No</th>
                <th>Camp Name</th>
                <th>Organization</th>
                <th>Region</th>
                <th>Distinct</th>
                <th>Township</th>
                <th>Reason</th>
                <th>Inactive Date</th>
            </tr>
        </thead>

        <tbody>

            @foreach($schools as $index => $school)
                <tr>
                    <td>{{ $index + 1 }}</td>
                    <td>{{ $school->school_name }}</td>
                    <td>{{ $school->school_organization }}</td>
                    <td>{{ $school->regionState->region_state_name ?? '-' }}</td>
                    <td>{{ $school->distinct->distinct_name ?? '-' }}</td>
                    <td>{{ $school->township->township_name ?? '-' }}</td>
                    <td>{{ $school->reason }}</td>
                    <td>{{ $school->inactive_date }}</td>
                </tr>
            @endforeach

        </tbody>
    </table>

</body>

</html>